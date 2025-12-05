namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8431 =
    | Foo of Foo8430
    | Bar

[<RequireQualifiedAccess>]
module Foo8431 =
    let foo: Foo8431 = Foo8431.Foo Foo8430.foo

    let tryGetFoo (foo: Foo8431) : Foo8430 option =
        match foo with
        | Foo8431.Foo foo -> Some foo
        | Foo8431.Bar -> None
