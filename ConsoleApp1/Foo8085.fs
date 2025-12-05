namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8085 =
    | Foo of Foo8084
    | Bar

[<RequireQualifiedAccess>]
module Foo8085 =
    let foo: Foo8085 = Foo8085.Foo Foo8084.foo

    let tryGetFoo (foo: Foo8085) : Foo8084 option =
        match foo with
        | Foo8085.Foo foo -> Some foo
        | Foo8085.Bar -> None
