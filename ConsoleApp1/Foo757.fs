namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo757 =
    | Foo of Foo756
    | Bar

[<RequireQualifiedAccess>]
module Foo757 =
    let foo: Foo757 = Foo757.Foo Foo756.foo

    let tryGetFoo (foo: Foo757) : Foo756 option =
        match foo with
        | Foo757.Foo foo -> Some foo
        | Foo757.Bar -> None
