namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9936 =
    | Foo of Foo9935
    | Bar

[<RequireQualifiedAccess>]
module Foo9936 =
    let foo: Foo9936 = Foo9936.Foo Foo9935.foo

    let tryGetFoo (foo: Foo9936) : Foo9935 option =
        match foo with
        | Foo9936.Foo foo -> Some foo
        | Foo9936.Bar -> None
