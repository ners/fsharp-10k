namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7873 =
    | Foo of Foo7872
    | Bar

[<RequireQualifiedAccess>]
module Foo7873 =
    let foo: Foo7873 = Foo7873.Foo Foo7872.foo

    let tryGetFoo (foo: Foo7873) : Foo7872 option =
        match foo with
        | Foo7873.Foo foo -> Some foo
        | Foo7873.Bar -> None
