namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4892 =
    | Foo of Foo4891
    | Bar

[<RequireQualifiedAccess>]
module Foo4892 =
    let foo: Foo4892 = Foo4892.Foo Foo4891.foo

    let tryGetFoo (foo: Foo4892) : Foo4891 option =
        match foo with
        | Foo4892.Foo foo -> Some foo
        | Foo4892.Bar -> None
