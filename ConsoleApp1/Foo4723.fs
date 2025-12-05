namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4723 =
    | Foo of Foo4722
    | Bar

[<RequireQualifiedAccess>]
module Foo4723 =
    let foo: Foo4723 = Foo4723.Foo Foo4722.foo

    let tryGetFoo (foo: Foo4723) : Foo4722 option =
        match foo with
        | Foo4723.Foo foo -> Some foo
        | Foo4723.Bar -> None
