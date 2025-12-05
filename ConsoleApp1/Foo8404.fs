namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8404 =
    | Foo of Foo8403
    | Bar

[<RequireQualifiedAccess>]
module Foo8404 =
    let foo: Foo8404 = Foo8404.Foo Foo8403.foo

    let tryGetFoo (foo: Foo8404) : Foo8403 option =
        match foo with
        | Foo8404.Foo foo -> Some foo
        | Foo8404.Bar -> None
