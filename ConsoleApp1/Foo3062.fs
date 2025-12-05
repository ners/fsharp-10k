namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3062 =
    | Foo of Foo3061
    | Bar

[<RequireQualifiedAccess>]
module Foo3062 =
    let foo: Foo3062 = Foo3062.Foo Foo3061.foo

    let tryGetFoo (foo: Foo3062) : Foo3061 option =
        match foo with
        | Foo3062.Foo foo -> Some foo
        | Foo3062.Bar -> None
