namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9174 =
    | Foo of Foo9173
    | Bar

[<RequireQualifiedAccess>]
module Foo9174 =
    let foo: Foo9174 = Foo9174.Foo Foo9173.foo

    let tryGetFoo (foo: Foo9174) : Foo9173 option =
        match foo with
        | Foo9174.Foo foo -> Some foo
        | Foo9174.Bar -> None
