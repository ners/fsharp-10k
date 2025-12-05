namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5348 =
    | Foo of Foo5347
    | Bar

[<RequireQualifiedAccess>]
module Foo5348 =
    let foo: Foo5348 = Foo5348.Foo Foo5347.foo

    let tryGetFoo (foo: Foo5348) : Foo5347 option =
        match foo with
        | Foo5348.Foo foo -> Some foo
        | Foo5348.Bar -> None
