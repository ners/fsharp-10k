namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2638 =
    | Foo of Foo2637
    | Bar

[<RequireQualifiedAccess>]
module Foo2638 =
    let foo: Foo2638 = Foo2638.Foo Foo2637.foo

    let tryGetFoo (foo: Foo2638) : Foo2637 option =
        match foo with
        | Foo2638.Foo foo -> Some foo
        | Foo2638.Bar -> None
