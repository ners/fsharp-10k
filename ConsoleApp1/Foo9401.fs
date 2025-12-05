namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9401 =
    | Foo of Foo9400
    | Bar

[<RequireQualifiedAccess>]
module Foo9401 =
    let foo: Foo9401 = Foo9401.Foo Foo9400.foo

    let tryGetFoo (foo: Foo9401) : Foo9400 option =
        match foo with
        | Foo9401.Foo foo -> Some foo
        | Foo9401.Bar -> None
