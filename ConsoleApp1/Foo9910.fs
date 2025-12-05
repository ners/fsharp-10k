namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9910 =
    | Foo of Foo9909
    | Bar

[<RequireQualifiedAccess>]
module Foo9910 =
    let foo: Foo9910 = Foo9910.Foo Foo9909.foo

    let tryGetFoo (foo: Foo9910) : Foo9909 option =
        match foo with
        | Foo9910.Foo foo -> Some foo
        | Foo9910.Bar -> None
