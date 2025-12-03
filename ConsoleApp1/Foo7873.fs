namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7873 = Foo of Foo7872 | Bar

[<RequireQualifiedAccess>]
module Foo7873 =
    let foo: Foo7873 = Foo7873.Foo Foo7872.foo
