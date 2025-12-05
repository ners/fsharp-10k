namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5513 =
    | Foo of Foo5512
    | Bar

[<RequireQualifiedAccess>]
module Foo5513 =
    let foo: Foo5513 = Foo5513.Foo Foo5512.foo

    let tryGetFoo (foo: Foo5513) : Foo5512 option =
        match foo with
        | Foo5513.Foo foo -> Some foo
        | Foo5513.Bar -> None
