namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5372 =
    | Foo of Foo5371
    | Bar

[<RequireQualifiedAccess>]
module Foo5372 =
    let foo: Foo5372 = Foo5372.Foo Foo5371.foo

    let tryGetFoo (foo: Foo5372) : Foo5371 option =
        match foo with
        | Foo5372.Foo foo -> Some foo
        | Foo5372.Bar -> None
