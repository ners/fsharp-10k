namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2942 = Foo of Foo2941 | Bar

[<RequireQualifiedAccess>]
module Foo2942 =
    let foo: Foo2942 = Foo2942.Foo Foo2941.foo
