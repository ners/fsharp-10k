namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2412 =
    | Foo of Foo2411
    | Bar

[<RequireQualifiedAccess>]
module Foo2412 =
    let foo: Foo2412 = Foo2412.Foo Foo2411.foo

    let tryGetFoo (foo: Foo2412) : Foo2411 option =
        match foo with
        | Foo2412.Foo foo -> Some foo
        | Foo2412.Bar -> None
