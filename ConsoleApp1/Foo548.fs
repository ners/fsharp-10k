namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo548 =
    | Foo of Foo547
    | Bar

[<RequireQualifiedAccess>]
module Foo548 =
    let foo: Foo548 = Foo548.Foo Foo547.foo

    let tryGetFoo (foo: Foo548) : Foo547 option =
        match foo with
        | Foo548.Foo foo -> Some foo
        | Foo548.Bar -> None
