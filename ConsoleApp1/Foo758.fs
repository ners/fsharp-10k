namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo758 =
    | Foo of Foo757
    | Bar

[<RequireQualifiedAccess>]
module Foo758 =
    let foo: Foo758 = Foo758.Foo Foo757.foo

    let tryGetFoo (foo: Foo758) : Foo757 option =
        match foo with
        | Foo758.Foo foo -> Some foo
        | Foo758.Bar -> None
