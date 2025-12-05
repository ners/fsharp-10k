namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo428 =
    | Foo of Foo427
    | Bar

[<RequireQualifiedAccess>]
module Foo428 =
    let foo: Foo428 = Foo428.Foo Foo427.foo

    let tryGetFoo (foo: Foo428) : Foo427 option =
        match foo with
        | Foo428.Foo foo -> Some foo
        | Foo428.Bar -> None
