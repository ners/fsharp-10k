namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9175 =
    | Foo of Foo9174
    | Bar

[<RequireQualifiedAccess>]
module Foo9175 =
    let foo: Foo9175 = Foo9175.Foo Foo9174.foo

    let tryGetFoo (foo: Foo9175) : Foo9174 option =
        match foo with
        | Foo9175.Foo foo -> Some foo
        | Foo9175.Bar -> None
