namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9423 =
    | Foo of Foo9422
    | Bar

[<RequireQualifiedAccess>]
module Foo9423 =
    let foo: Foo9423 = Foo9423.Foo Foo9422.foo

    let tryGetFoo (foo: Foo9423) : Foo9422 option =
        match foo with
        | Foo9423.Foo foo -> Some foo
        | Foo9423.Bar -> None
