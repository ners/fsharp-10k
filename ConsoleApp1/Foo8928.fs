namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8928 =
    | Foo of Foo8927
    | Bar

[<RequireQualifiedAccess>]
module Foo8928 =
    let foo: Foo8928 = Foo8928.Foo Foo8927.foo

    let tryGetFoo (foo: Foo8928) : Foo8927 option =
        match foo with
        | Foo8928.Foo foo -> Some foo
        | Foo8928.Bar -> None
