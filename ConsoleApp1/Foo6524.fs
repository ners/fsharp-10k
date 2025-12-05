namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6524 =
    | Foo of Foo6523
    | Bar

[<RequireQualifiedAccess>]
module Foo6524 =
    let foo: Foo6524 = Foo6524.Foo Foo6523.foo

    let tryGetFoo (foo: Foo6524) : Foo6523 option =
        match foo with
        | Foo6524.Foo foo -> Some foo
        | Foo6524.Bar -> None
