namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3184 =
    | Foo of Foo3183
    | Bar

[<RequireQualifiedAccess>]
module Foo3184 =
    let foo: Foo3184 = Foo3184.Foo Foo3183.foo

    let tryGetFoo (foo: Foo3184) : Foo3183 option =
        match foo with
        | Foo3184.Foo foo -> Some foo
        | Foo3184.Bar -> None
