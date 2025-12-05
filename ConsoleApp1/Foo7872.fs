namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7872 =
    | Foo of Foo7871
    | Bar

[<RequireQualifiedAccess>]
module Foo7872 =
    let foo: Foo7872 = Foo7872.Foo Foo7871.foo

    let tryGetFoo (foo: Foo7872) : Foo7871 option =
        match foo with
        | Foo7872.Foo foo -> Some foo
        | Foo7872.Bar -> None
