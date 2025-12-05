namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8866 =
    | Foo of Foo8865
    | Bar

[<RequireQualifiedAccess>]
module Foo8866 =
    let foo: Foo8866 = Foo8866.Foo Foo8865.foo

    let tryGetFoo (foo: Foo8866) : Foo8865 option =
        match foo with
        | Foo8866.Foo foo -> Some foo
        | Foo8866.Bar -> None
