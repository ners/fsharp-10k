namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo592 =
    | Foo of Foo591
    | Bar

[<RequireQualifiedAccess>]
module Foo592 =
    let foo: Foo592 = Foo592.Foo Foo591.foo

    let tryGetFoo (foo: Foo592) : Foo591 option =
        match foo with
        | Foo592.Foo foo -> Some foo
        | Foo592.Bar -> None
