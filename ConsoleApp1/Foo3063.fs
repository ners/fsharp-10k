namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3063 =
    | Foo of Foo3062
    | Bar

[<RequireQualifiedAccess>]
module Foo3063 =
    let foo: Foo3063 = Foo3063.Foo Foo3062.foo

    let tryGetFoo (foo: Foo3063) : Foo3062 option =
        match foo with
        | Foo3063.Foo foo -> Some foo
        | Foo3063.Bar -> None
