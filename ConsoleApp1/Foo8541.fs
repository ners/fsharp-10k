namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8541 =
    | Foo of Foo8540
    | Bar

[<RequireQualifiedAccess>]
module Foo8541 =
    let foo: Foo8541 = Foo8541.Foo Foo8540.foo

    let tryGetFoo (foo: Foo8541) : Foo8540 option =
        match foo with
        | Foo8541.Foo foo -> Some foo
        | Foo8541.Bar -> None
