namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6704 =
    | Foo of Foo6703
    | Bar

[<RequireQualifiedAccess>]
module Foo6704 =
    let foo: Foo6704 = Foo6704.Foo Foo6703.foo

    let tryGetFoo (foo: Foo6704) : Foo6703 option =
        match foo with
        | Foo6704.Foo foo -> Some foo
        | Foo6704.Bar -> None
