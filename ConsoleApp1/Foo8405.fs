namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8405 =
    | Foo of Foo8404
    | Bar

[<RequireQualifiedAccess>]
module Foo8405 =
    let foo: Foo8405 = Foo8405.Foo Foo8404.foo

    let tryGetFoo (foo: Foo8405) : Foo8404 option =
        match foo with
        | Foo8405.Foo foo -> Some foo
        | Foo8405.Bar -> None
