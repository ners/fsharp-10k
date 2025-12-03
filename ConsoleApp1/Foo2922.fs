namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2922 = Foo of Foo2921 | Bar

[<RequireQualifiedAccess>]
module Foo2922 =
    let foo: Foo2922 = Foo2922.Foo Foo2921.foo
