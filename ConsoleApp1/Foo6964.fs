namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6964 =
    | Foo of Foo6963
    | Bar

[<RequireQualifiedAccess>]
module Foo6964 =
    let foo: Foo6964 = Foo6964.Foo Foo6963.foo

    let tryGetFoo (foo: Foo6964) : Foo6963 option =
        match foo with
        | Foo6964.Foo foo -> Some foo
        | Foo6964.Bar -> None
