namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8459 =
    | Foo of Foo8458
    | Bar

[<RequireQualifiedAccess>]
module Foo8459 =
    let foo: Foo8459 = Foo8459.Foo Foo8458.foo

    let tryGetFoo (foo: Foo8459) : Foo8458 option =
        match foo with
        | Foo8459.Foo foo -> Some foo
        | Foo8459.Bar -> None
