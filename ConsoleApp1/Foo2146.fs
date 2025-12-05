namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2146 =
    | Foo of Foo2145
    | Bar

[<RequireQualifiedAccess>]
module Foo2146 =
    let foo: Foo2146 = Foo2146.Foo Foo2145.foo

    let tryGetFoo (foo: Foo2146) : Foo2145 option =
        match foo with
        | Foo2146.Foo foo -> Some foo
        | Foo2146.Bar -> None
