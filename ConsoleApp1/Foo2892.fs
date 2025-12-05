namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2892 =
    | Foo of Foo2891
    | Bar

[<RequireQualifiedAccess>]
module Foo2892 =
    let foo: Foo2892 = Foo2892.Foo Foo2891.foo

    let tryGetFoo (foo: Foo2892) : Foo2891 option =
        match foo with
        | Foo2892.Foo foo -> Some foo
        | Foo2892.Bar -> None
