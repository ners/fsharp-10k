namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8538 =
    | Foo of Foo8537
    | Bar

[<RequireQualifiedAccess>]
module Foo8538 =
    let foo: Foo8538 = Foo8538.Foo Foo8537.foo

    let tryGetFoo (foo: Foo8538) : Foo8537 option =
        match foo with
        | Foo8538.Foo foo -> Some foo
        | Foo8538.Bar -> None
