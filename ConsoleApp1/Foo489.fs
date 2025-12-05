namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo489 =
    | Foo of Foo488
    | Bar

[<RequireQualifiedAccess>]
module Foo489 =
    let foo: Foo489 = Foo489.Foo Foo488.foo

    let tryGetFoo (foo: Foo489) : Foo488 option =
        match foo with
        | Foo489.Foo foo -> Some foo
        | Foo489.Bar -> None
