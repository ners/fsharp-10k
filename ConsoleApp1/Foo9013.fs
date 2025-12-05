namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9013 =
    | Foo of Foo9012
    | Bar

[<RequireQualifiedAccess>]
module Foo9013 =
    let foo: Foo9013 = Foo9013.Foo Foo9012.foo

    let tryGetFoo (foo: Foo9013) : Foo9012 option =
        match foo with
        | Foo9013.Foo foo -> Some foo
        | Foo9013.Bar -> None
