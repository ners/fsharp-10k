namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8704 =
    | Foo of Foo8703
    | Bar

[<RequireQualifiedAccess>]
module Foo8704 =
    let foo: Foo8704 = Foo8704.Foo Foo8703.foo

    let tryGetFoo (foo: Foo8704) : Foo8703 option =
        match foo with
        | Foo8704.Foo foo -> Some foo
        | Foo8704.Bar -> None
