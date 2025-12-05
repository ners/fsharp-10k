namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8254 =
    | Foo of Foo8253
    | Bar

[<RequireQualifiedAccess>]
module Foo8254 =
    let foo: Foo8254 = Foo8254.Foo Foo8253.foo

    let tryGetFoo (foo: Foo8254) : Foo8253 option =
        match foo with
        | Foo8254.Foo foo -> Some foo
        | Foo8254.Bar -> None
