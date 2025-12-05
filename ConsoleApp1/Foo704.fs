namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo704 =
    | Foo of Foo703
    | Bar

[<RequireQualifiedAccess>]
module Foo704 =
    let foo: Foo704 = Foo704.Foo Foo703.foo

    let tryGetFoo (foo: Foo704) : Foo703 option =
        match foo with
        | Foo704.Foo foo -> Some foo
        | Foo704.Bar -> None
