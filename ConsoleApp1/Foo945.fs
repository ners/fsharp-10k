namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo945 =
    | Foo of Foo944
    | Bar

[<RequireQualifiedAccess>]
module Foo945 =
    let foo: Foo945 = Foo945.Foo Foo944.foo

    let tryGetFoo (foo: Foo945) : Foo944 option =
        match foo with
        | Foo945.Foo foo -> Some foo
        | Foo945.Bar -> None
