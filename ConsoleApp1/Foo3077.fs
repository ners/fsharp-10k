namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3077 =
    | Foo of Foo3076
    | Bar

[<RequireQualifiedAccess>]
module Foo3077 =
    let foo: Foo3077 = Foo3077.Foo Foo3076.foo

    let tryGetFoo (foo: Foo3077) : Foo3076 option =
        match foo with
        | Foo3077.Foo foo -> Some foo
        | Foo3077.Bar -> None
