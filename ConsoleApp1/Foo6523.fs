namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6523 =
    | Foo of Foo6522
    | Bar

[<RequireQualifiedAccess>]
module Foo6523 =
    let foo: Foo6523 = Foo6523.Foo Foo6522.foo

    let tryGetFoo (foo: Foo6523) : Foo6522 option =
        match foo with
        | Foo6523.Foo foo -> Some foo
        | Foo6523.Bar -> None
