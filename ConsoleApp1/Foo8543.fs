namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8543 =
    | Foo of Foo8542
    | Bar

[<RequireQualifiedAccess>]
module Foo8543 =
    let foo: Foo8543 = Foo8543.Foo Foo8542.foo

    let tryGetFoo (foo: Foo8543) : Foo8542 option =
        match foo with
        | Foo8543.Foo foo -> Some foo
        | Foo8543.Bar -> None
