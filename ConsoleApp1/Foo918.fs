namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo918 = Foo of Foo917 | Bar

[<RequireQualifiedAccess>]
module Foo918 =
    let foo: Foo918 = Foo918.Foo Foo917.foo
