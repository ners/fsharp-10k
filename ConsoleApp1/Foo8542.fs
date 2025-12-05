namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8542 =
    | Foo of Foo8541
    | Bar

[<RequireQualifiedAccess>]
module Foo8542 =
    let foo: Foo8542 = Foo8542.Foo Foo8541.foo

    let tryGetFoo (foo: Foo8542) : Foo8541 option =
        match foo with
        | Foo8542.Foo foo -> Some foo
        | Foo8542.Bar -> None
