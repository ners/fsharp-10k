namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9407 =
    | Foo of Foo9406
    | Bar

[<RequireQualifiedAccess>]
module Foo9407 =
    let foo: Foo9407 = Foo9407.Foo Foo9406.foo

    let tryGetFoo (foo: Foo9407) : Foo9406 option =
        match foo with
        | Foo9407.Foo foo -> Some foo
        | Foo9407.Bar -> None
