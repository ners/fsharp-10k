namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4757 =
    | Foo of Foo4756
    | Bar

[<RequireQualifiedAccess>]
module Foo4757 =
    let foo: Foo4757 = Foo4757.Foo Foo4756.foo

    let tryGetFoo (foo: Foo4757) : Foo4756 option =
        match foo with
        | Foo4757.Foo foo -> Some foo
        | Foo4757.Bar -> None
