namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8086 =
    | Foo of Foo8085
    | Bar

[<RequireQualifiedAccess>]
module Foo8086 =
    let foo: Foo8086 = Foo8086.Foo Foo8085.foo

    let tryGetFoo (foo: Foo8086) : Foo8085 option =
        match foo with
        | Foo8086.Foo foo -> Some foo
        | Foo8086.Bar -> None
