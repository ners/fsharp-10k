namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8983 =
    | Foo of Foo8982
    | Bar

[<RequireQualifiedAccess>]
module Foo8983 =
    let foo: Foo8983 = Foo8983.Foo Foo8982.foo

    let tryGetFoo (foo: Foo8983) : Foo8982 option =
        match foo with
        | Foo8983.Foo foo -> Some foo
        | Foo8983.Bar -> None
