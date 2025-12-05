namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9935 =
    | Foo of Foo9934
    | Bar

[<RequireQualifiedAccess>]
module Foo9935 =
    let foo: Foo9935 = Foo9935.Foo Foo9934.foo

    let tryGetFoo (foo: Foo9935) : Foo9934 option =
        match foo with
        | Foo9935.Foo foo -> Some foo
        | Foo9935.Bar -> None
