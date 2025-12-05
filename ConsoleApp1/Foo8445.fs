namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8445 =
    | Foo of Foo8444
    | Bar

[<RequireQualifiedAccess>]
module Foo8445 =
    let foo: Foo8445 = Foo8445.Foo Foo8444.foo

    let tryGetFoo (foo: Foo8445) : Foo8444 option =
        match foo with
        | Foo8445.Foo foo -> Some foo
        | Foo8445.Bar -> None
