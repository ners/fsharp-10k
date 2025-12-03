namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8975 = Foo of Foo8974 | Bar

[<RequireQualifiedAccess>]
module Foo8975 =
    let foo: Foo8975 = Foo8975.Foo Foo8974.foo
