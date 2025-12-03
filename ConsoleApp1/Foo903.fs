namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo903 = Foo of Foo902 | Bar

[<RequireQualifiedAccess>]
module Foo903 =
    let foo: Foo903 = Foo903.Foo Foo902.foo
