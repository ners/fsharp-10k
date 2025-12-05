namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4853 =
    | Foo of Foo4852
    | Bar

[<RequireQualifiedAccess>]
module Foo4853 =
    let foo: Foo4853 = Foo4853.Foo Foo4852.foo

    let tryGetFoo (foo: Foo4853) : Foo4852 option =
        match foo with
        | Foo4853.Foo foo -> Some foo
        | Foo4853.Bar -> None
