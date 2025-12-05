namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4250 =
    | Foo of Foo4249
    | Bar

[<RequireQualifiedAccess>]
module Foo4250 =
    let foo: Foo4250 = Foo4250.Foo Foo4249.foo

    let tryGetFoo (foo: Foo4250) : Foo4249 option =
        match foo with
        | Foo4250.Foo foo -> Some foo
        | Foo4250.Bar -> None
