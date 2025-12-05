namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo723 =
    | Foo of Foo722
    | Bar

[<RequireQualifiedAccess>]
module Foo723 =
    let foo: Foo723 = Foo723.Foo Foo722.foo

    let tryGetFoo (foo: Foo723) : Foo722 option =
        match foo with
        | Foo723.Foo foo -> Some foo
        | Foo723.Bar -> None
