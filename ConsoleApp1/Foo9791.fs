namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9791 =
    | Foo of Foo9790
    | Bar

[<RequireQualifiedAccess>]
module Foo9791 =
    let foo: Foo9791 = Foo9791.Foo Foo9790.foo

    let tryGetFoo (foo: Foo9791) : Foo9790 option =
        match foo with
        | Foo9791.Foo foo -> Some foo
        | Foo9791.Bar -> None
